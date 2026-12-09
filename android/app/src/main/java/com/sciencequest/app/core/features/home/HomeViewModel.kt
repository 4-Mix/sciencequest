package com.sciencequest.app.features.home

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.sciencequest.app.core.network.ApiConfig
import com.sciencequest.app.core.network.HealthApi
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

sealed interface BackendStatus {

    data object Idle : BackendStatus

    data object Loading : BackendStatus

    data object Connected : BackendStatus

    data class Error(
        val message: String
    ) : BackendStatus

}

class HomeViewModel : ViewModel() {

    private val retrofit = Retrofit.Builder()
        .baseUrl(ApiConfig.BASE_URL)
        .addConverterFactory(GsonConverterFactory.create())
        .build()

    private val healthApi =
        retrofit.create(HealthApi::class.java)

    private val _backendStatus =
        MutableStateFlow<BackendStatus>(BackendStatus.Idle)

    val backendStatus: StateFlow<BackendStatus> =
        _backendStatus

    fun checkBackend() {

        viewModelScope.launch {

            _backendStatus.value = BackendStatus.Loading

            try {

                val response = healthApi.checkHealth()

                _backendStatus.value =
                    if (response.status.equals(
                            "Healthy",
                            ignoreCase = true
                        )
                    ) {
                        BackendStatus.Connected
                    } else {
                        BackendStatus.Error(
                            "Il backend non risulta operativo"
                        )
                    }

            } catch (exception: Exception) {

                _backendStatus.value = BackendStatus.Error(
                    exception.localizedMessage
                        ?: "Errore di connessione"
                )

            }
        }
    }
}