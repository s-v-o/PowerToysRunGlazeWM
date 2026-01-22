# PowerToys Run Plugin for GlazeWM

This is a Proof-of-concept and early alpha project.
It is not production ready, but should not do any harm.
But I take no warranty when anything goes wrong.

The target of this project is to provide a plugin for PowerToys Run, so that the user could choose an open [GlazeWM](https://github.com/glzr-io/glazewm) managed window. Then the focus should switch to that workspace and window. 

For this it is currently using the hard coded path to the glazewm executable (C:\Program Files\glzr.io\GlazeWM\cli\glazewm.exe) to get the windows by workspace.

If the user choose one window SetForegroundWindow (user32.dll) is called to put the window to foreground.
GlazeWM should automatically focus the workspace, when a window in this workspace will get the focus.

## ToDo

- [ ] It seems, that it is not working in every case
- [ ] Migrate to the new PowerToys command palette


