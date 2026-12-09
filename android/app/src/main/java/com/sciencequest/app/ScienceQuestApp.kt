package com.sciencequest.app

import androidx.compose.runtime.Composable
import androidx.lifecycle.viewmodel.compose.viewModel
import com.sciencequest.app.features.home.HomeScreen
import com.sciencequest.app.features.home.HomeViewModel
import com.sciencequest.app.ui.theme.ScienceQuestTheme

@Composable
fun ScienceQuestApp() {

    ScienceQuestTheme {

        val homeViewModel: HomeViewModel = viewModel()

        HomeScreen(
            viewModel = homeViewModel
        )

    }
}