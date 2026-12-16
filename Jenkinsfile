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

        // ===== ЧАСТЬ 7: ИНТЕГРАЦИЯ МОНИТОРИНГА В CI/CD =====

        stage('Smoke Test') {
            steps {
                echo 'Smoke Test: проверка /health...'
                bat 'curl.exe -f http://localhost:8081/health || exit 1'
            }
        }

        stage('Check Metrics') {
            steps {
                echo 'Проверка метрик Prometheus...'
                bat 'curl.exe -f "http://localhost:9090/api/v1/query?query=up" || exit 1'
            }
        }

        stage('Verify up') {
    steps {
        script {
            def resp = bat(
                script: 'curl.exe -s -G "http://localhost:9090/api/v1/query" --data-urlencode "query=up{job=\\"node\\"}"',
                returnStdout: true
            ).trim()
            // убираем возможные строки cmd-префикса
            def jsonStart = resp.indexOf('{')
            if (jsonStart > 0) { resp = resp.substring(jsonStart) }
            def json = new groovy.json.JsonSlurper().parseText(resp)
            def value = json.data.result[0].value[1]
            echo "up{job=node} = ${value}"
            if (value != "1") {
                error("Target node is DOWN — pipeline failed")
            }
        }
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