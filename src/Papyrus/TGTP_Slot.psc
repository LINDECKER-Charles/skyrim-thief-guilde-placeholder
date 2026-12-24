ScriptName TGTP_Slot Extends ObjectReference
{Glass cast of a trophy that the player took: puts it back on its shelf.}

TGTP_Placeholder Property Placeholder Auto
TGTP_Shelf Property Shelf Auto
Message Property AbsentMessage Auto
{The player does not carry it.}

Event OnActivate(ObjectReference akActionRef)
	If akActionRef != Game.GetPlayer()
		Return
	EndIf
	If Placeholder.TakeBack(akActionRef)
		Shelf.Watch()
	Else
		AbsentMessage.Show()
	EndIf
EndEvent
