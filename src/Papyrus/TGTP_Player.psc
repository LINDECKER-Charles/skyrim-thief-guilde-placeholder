ScriptName TGTP_Player Extends ReferenceAlias
{A save is loaded: another mod may have moved the shelves, or the player may stand in front of them.}

Event OnPlayerLoadGame()
	TGTP_Shelf Shelf = GetOwningQuest() as TGTP_Shelf
	Shelf.Settle()
	; A quest that starts with the game does not always do so in a save made before it existed.
	If Shelf.Menu && !Shelf.Menu.IsRunning()
		Shelf.Menu.Start()
	EndIf
EndEvent
