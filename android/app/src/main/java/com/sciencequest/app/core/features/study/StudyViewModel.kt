package com.sciencequest.app.features.study

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.sciencequest.app.core.network.ApiConfig
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

sealed interface StudyUiState {
    data object Idle : StudyUiState
    data object Loading : StudyUiState
    data class Success(
        val session: StudySessionResponse
    ) : StudyUiState
    data class Error(
        val message: String
    ) : StudyUiState
}

class StudyViewModel : ViewModel() {

    private val api = Retrofit.Builder()
        .baseUrl(ApiConfig.BASE_URL)
        .addConverterFactory(GsonConverterFactory.create())
        .build()
        .create(StudyApi::class.java)

    private val _uiState =
        MutableStateFlow<StudyUiState>(StudyUiState.Idle)

    val uiState: StateFlow<StudyUiState> = _uiState

    fun createSession(
        subject: String,
        topic: String,
        goal: String
    ) {
        if (topic.isBlank()) {
            _uiState.value =
                StudyUiState.Error("Inserisci un argomento.")
            return
        }

        viewModelScope.launch {
            _uiState.value = StudyUiState.Loading

            try {
                val request = CreateStudySessionRequest(
                    studentId = "11111111-1111-1111-1111-111111111111",
                    subject = subject,
                    topic = topic.trim(),
                    goal = goal
                )

                val session = api.createSession(request)

                _uiState.value =
                    StudyUiState.Success(session)

            } catch (exception: Exception) {
                _uiState.value = StudyUiState.Error(
                    exception.localizedMessage
                        ?: "Errore durante la creazione della sessione."
                )
            }
        }
    }

    fun reset() {
        _uiState.value = StudyUiState.Idle
    }
}