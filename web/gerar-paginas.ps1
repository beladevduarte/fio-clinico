# Transforma em imagem as páginas dos laudos fictícios usados nas telas. Usa o leitor de PDF do próprio Windows.
param([string]$Pessoa = 'p04', [int]$Largura = 1190)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Runtime.WindowsRuntime
$null = [Windows.Storage.StorageFile, Windows.Storage, ContentType = WindowsRuntime]
$null = [Windows.Data.Pdf.PdfDocument, Windows.Data.Pdf, ContentType = WindowsRuntime]
$null = [Windows.Data.Pdf.PdfPageRenderOptions, Windows.Data.Pdf, ContentType = WindowsRuntime]
$null = [Windows.Storage.Streams.InMemoryRandomAccessStream, Windows.Storage.Streams, ContentType = WindowsRuntime]

$metodos = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 }
$comRetorno = ($metodos | Where-Object { $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' })[0]
$semRetorno = ($metodos | Where-Object { $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncAction' })[0]
function Wait-Operacao($operacao, $tipo) {
    $tarefa = $comRetorno.MakeGenericMethod($tipo).Invoke($null, @($operacao))
    $tarefa.Wait()
    $tarefa.Result
}

$laudos = Join-Path $PSScriptRoot '..\laudos' | Resolve-Path
foreach ($pdf in Get-ChildItem $laudos -Filter "$Pessoa-*.pdf") {
    $arquivo = Wait-Operacao ([Windows.Storage.StorageFile]::GetFileFromPathAsync($pdf.FullName)) ([Windows.Storage.StorageFile])
    $documento = Wait-Operacao ([Windows.Data.Pdf.PdfDocument]::LoadFromFileAsync($arquivo)) ([Windows.Data.Pdf.PdfDocument])
    for ($i = 0; $i -lt $documento.PageCount; $i++) {
        $opcoes = New-Object Windows.Data.Pdf.PdfPageRenderOptions
        $opcoes.DestinationWidth = $Largura
        $memoria = New-Object Windows.Storage.Streams.InMemoryRandomAccessStream
        $semRetorno.Invoke($null, @($documento.GetPage($i).RenderToStreamAsync($memoria, $opcoes))).Wait()
        $entrada = [System.IO.WindowsRuntimeStreamExtensions]::AsStreamForRead($memoria.GetInputStreamAt(0))
        $saida = [IO.File]::Create((Join-Path $PSScriptRoot "paginas\$($pdf.BaseName)-$($i + 1).png"))
        $entrada.CopyTo($saida)
        $saida.Close()
    }
}
