ScriptName TGTP_Loan Extends ObjectReference
{Trophy on its shelf that the player can take, when the rule allows it.}

TGTP_Placeholder Property Placeholder Auto

; Both events matter, as for the objects that the base game holds still.
Event OnLoad()
	TGTP_Room.Hold(Self)
EndEvent

Event OnCellAttach()
	TGTP_Room.Hold(Self)
EndEvent

Event OnActivate(ObjectReference akActionRef)
	If akActionRef == Game.GetPlayer()
		Placeholder.Lend(akActionRef)
	EndIf
EndEvent
