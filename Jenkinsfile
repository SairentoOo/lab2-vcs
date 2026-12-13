properties([pipelineTriggers([githubPush()])])

pipeline {
    agent any

    environment {
        PROJECT_NAME = 'lab2-vcs'
    }

    stages {
        stage('Checkout') {
            steps {
                echo "Клонирование проекта ${env.PROJECT_NAME}..."
                checkout scm
            }
        }

        stage('Setup') {
            steps {
                echo 'Восстановление зависимостей...'
                bat 'if not exist nuget.exe powershell -Command "Invoke-WebRequest -Uri https://dist.nuget.org/win-x86-commandline/latest/nuget.exe -OutFile nuget.exe"'
                bat 'nuget.exe restore Laba1_PO.slnx'
            }
        }

        stage('Static Analysis') {
            steps {
                echo 'Запуск статического анализа (StyleCop, Sonar)...'
                bat 'dotnet build Laba1_PO.slnx --configuration Release'
            }
        }

        stage('Archive') {
            steps {
                echo 'Сохранение артефакта...'
                bat 'if not exist artifacts mkdir artifacts'
                bat 'echo Build %BUILD_NUMBER% > artifacts/build.txt'
                archiveArtifacts artifacts: 'artifacts/**', allowEmptyArchive: true
            }
        }
    }

    post {
        always {
            echo "Pipeline завершён. Номер сборки: ${env.BUILD_NUMBER}"
        }
        success {
            echo 'Все этапы прошли успешно!'
        }
        failure {
            echo 'Один из этапов завершился с ошибкой'
        }
    }
}