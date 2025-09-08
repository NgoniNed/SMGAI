Sentience Mind Garden AI (SMGAI)

Overview

SMGAI is a mental wellness application designed to help users to cultivate inner strength and resilience through guided journaling and sentiment analysis. By tracking their thoughts and emotions, users can gain valuable insights into their mental well being and identify patterns that may be affecting their mood.

Features

User Authentication
Secure registration and login functionality.
Profile Management
Users can create and update their profiles with personal information.
Journaling:
Text editor allows users to create and save journal entries.
Sentiment Analysis
Machine learning algorithms analyze journal entries to detect and display sentiment (positive/negative) and provide a sentiment score.
Psychologist Review
Allows psychologists to review user data and retrain sentiment models for improved accuracy.

Technologies

Backend:.NET 5.0 Web API (`BackedKestrel`)
    • Microsoft.ML (for sentiment analysis)
    • Entity Framework Core (for data access)
    • SQLite (Database)
Frontend:Blazor Server (`SMGAIBlazorServer`)
    • C#
    • HTML/CSS
    • JavaScript (for Quill Editor integration)
Desktop Frontend (Legacy):GTK(`SMGAIGTK`)
    • C#
    • GTK+
Containerization:
    • Docker
    • Docker Compose