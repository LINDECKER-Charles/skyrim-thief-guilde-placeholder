ScriptName TGTP_Trophy Extends ObjectReference
{Trophy on its shelf for good: it can be looked at, not taken nor pushed.}

Message Property KeptMessage Auto

; Both events matter, as for the objects that the base game holds still.
Event OnLoad()
	TGTP_Room.Hold(Self)
EndEvent

Event OnCellAttach()
	TGTP_Room.Hold(Self)
EndEvent

Event OnActivate(ObjectReference akActionRef)
	If akActionRef == Game.GetPlayer()
		KeptMessage.Show()
	EndIf
EndEvent
