package com.sciencequest.app.features.study

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import androidx.lifecycle.compose.collectAsStateWithLifecycle

@Composable
fun StudyScreen(
    viewModel: StudyViewModel,
    onBack: () -> Unit
) {
    val state by viewModel.uiState.collectAsStateWithLifecycle()

    var subject by remember { mutableStateOf("Mathematics") }
    var topic by remember { mutableStateOf("") }
    var goal by remember { mutableStateOf("UnderstandLesson") }

    Column(
        modifier = Modifier
            .fillMaxSize()
            .verticalScroll(rememberScrollState())
            .padding(24.dp),
        verticalArrangement = Arrangement.spacedBy(16.dp)
    ) {

        Text(
            text = "⚽ Nuova missione",
            style = MaterialTheme.typography.headlineMedium
        )

        Text("Cosa devi studiare oggi?")

        Text(
            "Materia",
            style = MaterialTheme.typography.titleMedium
        )

        listOf(
            "Mathematics" to "📘 Matematica",
            "Physics" to "⚡ Fisica",
            "Chemistry" to "🧪 Chimica"
        ).forEach { (value, label) ->

            Row(
                verticalAlignment = Alignment.CenterVertically
            ) {
                RadioButton(
                    selected = subject == value,
                    onClick = { subject = value }
                )

                Text(label)
            }
        }

        OutlinedTextField(
            value = topic,
            onValueChange = { topic = it },
            label = { Text("Argomento") },
            placeholder = {
                Text("Es. Equazioni di primo grado")
            },
            modifier = Modifier.fillMaxWidth(),
            singleLine = true
        )

        Text(
            "Obiettivo",
            style = MaterialTheme.typography.titleMedium
        )

        listOf(
            "UnderstandLesson" to "📖 Capire la lezione",
            "Homework" to "✍️ Fare i compiti",
            "PrepareExam" to "🎯 Preparare una verifica"
        ).forEach { (value, label) ->

            Row(
                verticalAlignment = Alignment.CenterVertically
            ) {
                RadioButton(
                    selected = goal == value,
                    onClick = { goal = value }
                )

                Text(label)
            }
        }

        Button(
            onClick = {
                viewModel.createSession(
                    subject,
                    topic,
                    goal
                )
            },
            enabled = state !is StudyUiState.Loading,
            modifier = Modifier.fillMaxWidth()
        ) {
            Text("Inizia allenamento")
        }

        when (val current = state) {

            StudyUiState.Idle -> Unit

            StudyUiState.Loading -> {
                CircularProgressIndicator()
            }

            is StudyUiState.Success -> {
                Card {
                    Column(
                        modifier = Modifier.padding(16.dp)
                    ) {
                        Text("🏆 Missione creata!")

                        Spacer(Modifier.height(8.dp))

                        Text("Argomento: ${current.session.topic}")
                        Text("Stato: ${current.session.status}")
                    }
                }
            }

            is StudyUiState.Error -> {
                Text(
                    current.message,
                    color = MaterialTheme.colorScheme.error
                )
            }
        }

        OutlinedButton(
            onClick = onBack,
            modifier = Modifier.fillMaxWidth()
        ) {
            Text("Torna alla Home")
        }
    }
}