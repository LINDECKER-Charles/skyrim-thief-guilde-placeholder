ScriptName TGTP_Trophy Extends ObjectReference
{Trophy on its shelf for good: it can be looked at, not taken nor pushed.}

Message Property KeptMessage Auto

; Both events matter, as for the objects that the base game holds still.
Event OnLoad()
	Hold()
EndEvent

Event OnCellAttach()
	Hold()
EndEvent

; The model is the one of the object in the hand: without this, a blow would knock it off the shelf.
Function Hold()
	If Is3DLoaded()
		SetMotionType(Motion_Keyframed, True)
	EndIf
EndFunction

Event OnActivate(ObjectReference akActionRef)
	If akActionRef == Game.GetPlayer()
		KeptMessage.Show()
	EndIf
EndEvent
