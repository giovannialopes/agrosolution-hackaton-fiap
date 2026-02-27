FROM jenkins/jenkins:lts-jdk17

ENV JAVA_OPTS="-Djenkins.install.runSetupWizard=false"

COPY init-jenkins.groovy /usr/share/jenkins/ref/init.groovy.d/init-jenkins.groovy

RUN jenkins-plugin-cli --plugins \
    workflow-aggregator \
    pipeline-stage-view \
    git \
    docker-workflow \
    docker-plugin \
    blueocean \
    locale
