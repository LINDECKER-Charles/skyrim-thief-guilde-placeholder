ScriptName TGTP_Menu Extends SKI_ConfigBase
{Page of the mod in the menu of SkyUI. Without SkyUI this script does not load, and the rest of the mod never calls it: the two globals can be set from the console.}

GlobalVariable Property ShowHints Auto
GlobalVariable Property LockTrophies Auto
TGTP_Shelf Property Shelf Auto

Event OnConfigInit()
	ModName = "Thieves Guild Trophies"
EndEvent

Event OnPageReset(String asPage)
	SetCursorFillMode(TOP_TO_BOTTOM)
	AddToggleOptionST("Hints", "Show the hints", AreHintsShown())
	AddToggleOptionST("Taking", "Allow taking trophies back", IsTakingAllowed())
EndEvent

Bool Function AreHintsShown()
	Return ShowHints.GetValue() != 0.0
EndFunction

Bool Function IsTakingAllowed()
	Return LockTrophies.GetValue() == 0.0
EndFunction

Function SetHints(Bool abShown)
	ShowHints.SetValue(abShown as Float)
	SetToggleOptionValueST(abShown)
EndFunction

Function SetTaking(Bool abAllowed)
	LockTrophies.SetValue((!abAllowed) as Float)
	SetToggleOptionValueST(abAllowed)
	Shelf.Watch()
EndFunction

State Hints
	Event OnSelectST()
		SetHints(!AreHintsShown())
	EndEvent

	Event OnDefaultST()
		SetHints(True)
	EndEvent

	Event OnHighlightST()
		SetInfoText("On: examining a glass trophy names its quest and tells where to look.\nOff: it only tells that the trophy is missing.")
	EndEvent
EndState

State Taking
	Event OnSelectST()
		SetTaking(!IsTakingAllowed())
	EndEvent

	Event OnDefaultST()
		SetTaking(False)
	EndEvent

	Event OnHighlightST()
		SetInfoText("On: the seven items given to Delvin Mallory can be taken from their shelf. Activate the glass they leave to put them back.\nOff: they stay on display. The gifts of the Guild and the crown never leave.")
	EndEvent
EndState
