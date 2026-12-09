package com.sciencequest.app.features.study

import retrofit2.http.Body
import retrofit2.http.POST

data class CreateStudySessionRequest(
    val studentId: String,
    val subject: String,
    val topic: String,
    val goal: String
)

data class StudySessionResponse(
    val id: String,
    val studentId: String,
    val subject: String,
    val topic: String,
    val goal: String,
    val status: String,
    val createdAt: String
)

interface StudyApi {

    @POST("api/v1/study-sessions")
    suspend fun createSession(
        @Body request: CreateStudySessionRequest
    ): StudySessionResponse
}