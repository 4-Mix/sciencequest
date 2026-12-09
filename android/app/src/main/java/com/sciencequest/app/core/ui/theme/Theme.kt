package com.sciencequest.app.ui.theme

import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.darkColorScheme
import androidx.compose.material3.lightColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.ui.graphics.Color

private val ScienceBlue = Color(0xFF2563EB)
private val ScienceGreen = Color(0xFF84CC16)
private val ScienceDark = Color(0xFF172554)

private val LightColors = lightColorScheme(
    primary = ScienceBlue,
    secondary = ScienceGreen,
    background = Color(0xFFF3F6FB),
    surface = Color.White,
    onPrimary = Color.White,
    onBackground = ScienceDark
)

private val DarkColors = darkColorScheme(
    primary = Color(0xFF93C5FD),
    secondary = ScienceGreen,
    background = Color(0xFF0F172A),
    surface = Color(0xFF1E293B),
    onPrimary = ScienceDark,
    onBackground = Color.White
)

@Composable
fun ScienceQuestTheme(
    darkTheme: Boolean = false,
    content: @Composable () -> Unit
) {

    MaterialTheme(
        colorScheme = if (darkTheme) DarkColors else LightColors,
        content = content
    )

}