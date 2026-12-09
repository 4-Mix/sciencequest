package com.sciencequest.app

import androidx.compose.runtime.*
import androidx.lifecycle.viewmodel.compose.viewModel
import com.sciencequest.app.features.home.HomeScreen
import com.sciencequest.app.features.home.HomeViewModel
import com.sciencequest.app.features.study.StudyScreen
import com.sciencequest.app.features.study.StudyViewModel
import com.sciencequest.app.ui.theme.ScienceQuestTheme

@Composable
fun ScienceQuestApp() {

    var currentScreen by remember {
        mutableStateOf("home")
    }

    ScienceQuestTheme {

        when (currentScreen) {

            "home" -> {
                val homeViewModel: HomeViewModel = viewModel()

                HomeScreen(
                    viewModel = homeViewModel,
                    onStartStudy = {
                        currentScreen = "study"
                    }
                )
            }

            "study" -> {
                val studyViewModel: StudyViewModel = viewModel()

                StudyScreen(
                    viewModel = studyViewModel,
                    onBack = {
                        currentScreen = "home"
                    }
                )
            }
        }
    }
}