<#
Opens every form of the compiled program outside the visible screen, uses the two forms that need no
database or dialog, and optionally saves a picture of each form.

powershell -STA -ExecutionPolicy Bypass -File tests\ui-smoke.ps1 -Exe bin\Release\FDPSS06.exe [-Pictures docs]
#>
param([Parameter(Mandatory)] [string] $Exe, [string] $Pictures)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$assembly = [Reflection.Assembly]::LoadFrom((Resolve-Path $Exe).Path)
$script:failed = 0

function Open-Form([string] $Name) {
    $form = [Activator]::CreateInstance(($assembly.GetTypes() | Where-Object Name -eq $Name))
    $form.StartPosition = 'Manual'
    $form.Location = New-Object Drawing.Point(-3000, -3000)
    $form.ShowInTaskbar = $false
    $form.Show()
    $form
}
function Get-Control($Form, [string] $Name) { $Form.Controls.Find($Name, $true)[0] }
function Save-Picture($Form) {
    if (-not $Pictures) { return }
    $bitmap = New-Object Drawing.Bitmap($Form.Width, $Form.Height)
    $Form.DrawToBitmap($bitmap, (New-Object Drawing.Rectangle(0, 0, $Form.Width, $Form.Height)))
    $bitmap.Save((Join-Path (Resolve-Path $Pictures) "$($Form.Name).png"))
}
function Assert-Equal([string] $What, $Actual, $Expected) {
    if ("$Actual" -eq "$Expected") { "PASS $What => $Actual" }
    else { "FAIL $What => $Actual (expected $Expected)"; $script:failed++ }
}

foreach ($name in 'FrmLogin', 'FrmMenu', 'FrmImagen', 'Frmtexto') {
    $form = Open-Form $name
    Assert-Equal "$name opens" $form.Visible $true
    Save-Picture $form
    $form.Close()
}

$form = Open-Form 'FrmCalcularEdad'
$birth = (Get-Date).AddYears(-30).AddDays(-1)
(Get-Control $form 'TxtFecha').Text = $birth.ToString('ddMMyyyy')
(Get-Control $form 'btnCalcular').PerformClick()
Assert-Equal 'age, the day after the 30th birthday' (Get-Control $form 'LblEdad').Text 30
Save-Picture $form
(Get-Control $form 'btnlimpiar').PerformClick()
Assert-Equal 'clear button' (Get-Control $form 'TxtFecha').Text ''
$form.Close()

$form = Open-Form 'FrmTransferir'
(Get-Control $form 'TxtExtension').Text = '5'
(Get-Control $form 'btnTransferir').PerformClick()
Assert-Equal 'extension 5' (Get-Control $form 'lblExtension').Text 'Transfer to Accounting'
Save-Picture $form
$form.Close()
exit $script:failed
