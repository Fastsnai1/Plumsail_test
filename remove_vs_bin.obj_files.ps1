get-childitem -Include bin -Recurse -force | Remove-Item -Force -Recurse -Verbose
get-childitem -Include obj -Recurse -force | Remove-Item -Force -Recurse -Verbose
get-childitem -Include .vs -Recurse -force | Remove-Item -Force -Recurse -Verbose
write-host end.
write-host pause.
cmd /c Pause | Out-Null
