ScriptName TGTP_Player Extends ReferenceAlias
{A save is loaded: another mod may have moved the shelves, or the player may stand in front of them.}

Event OnPlayerLoadGame()
	(GetOwningQuest() as TGTP_Shelf).Settle()
EndEvent
