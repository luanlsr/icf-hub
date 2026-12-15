param([switch]$KeepRunning)

$ErrorActionPreference = 'Stop'
$projectRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$composeFile = Join-Path $PSScriptRoot 'compose.tests.yml'
$testProject = Join-Path $projectRoot 'apps/api/tests/IcfHub.Api.Tests/IcfHub.Api.Tests.csproj'
$previousConnection = $env:ICFHUB_TEST_POSTGRES
$previousCliHome = $env:DOTNET_CLI_HOME

try {
    & docker compose -p icfhub-security-tests -f $composeFile up -d --wait
    if ($LASTEXITCODE -ne 0) { throw 'Não foi possível iniciar o PostgreSQL isolado de testes.' }
    $env:ICFHUB_TEST_POSTGRES = 'Host=127.0.0.1;Port=25439;Database=icfhub_security_tests;Username=icfhub_test_admin;Password=local-test-only'
    $env:DOTNET_CLI_HOME = Join-Path $projectRoot '.dotnet-cli'
    & dotnet test $testProject --no-restore --disable-build-servers -p:NuGetAudit=false -v:minimal
    if ($LASTEXITCODE -ne 0) { throw 'A suíte de isolamento falhou.' }
}
finally {
    $env:ICFHUB_TEST_POSTGRES = $previousConnection
    $env:DOTNET_CLI_HOME = $previousCliHome
    if (!$KeepRunning) {
        # Only stop this project's test service. Preserve its data for inspection.
        & docker compose -p icfhub-security-tests -f $composeFile stop
    }
}
