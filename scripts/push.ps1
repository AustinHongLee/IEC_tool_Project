<#!
.SYNOPSIS
  初始化/更新 Git 並推送到遠端倉庫。
.PARAMETER Remote
  遠端 Git URL，預設 https://github.com/AustinHongLee/IEC_tool_Project.git
.PARAMETER Branch
  分支名稱，預設 main
.PARAMETER Force
  使用 --force-with-lease 推送（請謹慎使用）
#>
param(
  [string]$Remote = "https://github.com/AustinHongLee/IEC_tool_Project.git",
  [string]$Branch = "main",
  [switch]$Force
)

$ErrorActionPreference = 'Stop'
function Write-Info($m){ Write-Host "[INFO] $m" -ForegroundColor Cyan }
function Write-Err($m){ Write-Host "[ERROR] $m" -ForegroundColor Red }

Push-Location "$PSScriptRoot\.."
try {
  if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    Write-Err "找不到 git，請先安裝 Git（https://git-scm.com/download/win），或用 winget: winget install --id Git.Git -e --source winget"
    exit 1
  }

  $isRepo = Test-Path .git
  if (-not $isRepo) {
    Write-Info "初始化 Git repo…"
    git init | Out-Null
  }

  # 確認目前分支
  $currentBranch = ""
  try { $currentBranch = (git rev-parse --abbrev-ref HEAD).Trim() } catch {}
  if (-not $currentBranch -or $currentBranch -eq "HEAD") {
    Write-Info "切換/建立分支 $Branch…"
    git checkout -B $Branch | Out-Null
  } elseif ($currentBranch -ne $Branch) {
    Write-Info "切換到分支 $Branch…（目前 $currentBranch）"
    git checkout -B $Branch | Out-Null
  }

  Write-Info "加入變更並提交…"
  git add -A
  $hasChanges = $false
  try {
    $status = git status --porcelain
    if ($status) { $hasChanges = $true }
  } catch {}
  if ($hasChanges) {
    git commit -m "chore: initial import + scripts (beginner/stop/push) and README updates" | Out-Null
  } else {
    Write-Info "沒有新的變更可提交，略過 commit"
  }

  Write-Info "設定遠端 origin：$Remote"
  $hasOrigin = $false
  try { git remote get-url origin | Out-Null; $hasOrigin = $true } catch {}
  if ($hasOrigin) {
    git remote set-url origin $Remote
  } else {
    git remote add origin $Remote
  }

  Write-Info "推送到遠端… ($Branch)"
  if ($Force) {
    git push -u origin $Branch --force-with-lease
  } else {
    git push -u origin $Branch
  }

  Write-Host "完成推送。" -ForegroundColor Green
}
catch {
  Write-Err $_
  exit 1
}
finally {
  Pop-Location
}
