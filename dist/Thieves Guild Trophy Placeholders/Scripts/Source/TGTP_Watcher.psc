ScriptName TGTP_Watcher Extends ObjectReference
{Marker in the Cistern: the player comes in.}

TGTP_Shelf Property Shelf Auto

Event OnCellAttach()
	Shelf.Watch()
EndEvent
