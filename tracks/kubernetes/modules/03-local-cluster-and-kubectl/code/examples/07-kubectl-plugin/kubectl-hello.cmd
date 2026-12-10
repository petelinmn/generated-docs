@echo off
rem Example: the same kubectl plugin for Windows.
rem
rem Module: kubernetes/03-local-cluster-and-kubectl (expert)
rem kubectl on Windows runs only plugins with a PATHEXT extension (.exe, .cmd, ...):
rem the extensionless bash script next to this file is listed but cannot be started.
rem Run:   set PATH=%CD%\examples\07-kubectl-plugin;%PATH% ^& kubectl hello a b
rem Tests: bats tests (from the code/ folder)
echo plugin hello, args: %*
