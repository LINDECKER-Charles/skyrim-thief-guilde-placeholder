ScriptName TGTP_Placeholder Extends ObjectReference
{Glass cast of one trophy of the Thieves Guild: shown until the trophy is on its shelf, and tells where to look for it.}

ObjectReference Property Original Auto
{Object of the base game, which its quest enables on the shelf. None while it is out of memory: the pitcher is not persistent without the Unofficial Patch.}
ObjectReference Property Trophy Auto
{Copy that nobody can take, shown in place of the original. None when the original does the job by itself.}
Quest Property Source Auto
Int Property EarnedStage Auto
{Stage of the quest that puts the original on its shelf.}
Int Property FoundStage Auto
{Stage reached once the player has the object, before giving it. 0: none.}
Message Property Hint Auto
Message Property FoundHint Auto
{None when FoundStage is 0.}
GlobalVariable Property Progress Auto
{Number that the hint shows. May be None.}

; The original stood on its shelf, and gave way to the copy.
Bool Replaced = False

Function Settle(ObjectReference akAnchor)
	; The original waits at its exact place until it is earned, wherever another mod wants it. Later it may be in a bag or on the floor: the cast then keeps its own
	; place, which is the one of the base game as long as it has not left our room.
	ObjectReference Place = Self
	If Original && !IsEarned()
		Place = Original
	EndIf
	TGTP_Room.Bring(Self, Place, akAnchor)
	If Trophy
		TGTP_Room.Bring(Trophy, Self, akAnchor)
	EndIf
EndFunction

Bool Function IsEarned()
	Return Replaced || Source.GetStageDone(EarnedStage) || (Original && Original.IsEnabled())
EndFunction

; Only while the Cistern is loaded: the cells of the objects are compared.
Function Refresh(Bool abLocked)
	Bool Earned = IsEarned()
	Show(Self, !Earned)
	If !Trophy
		Return
	EndIf
	If Earned && abLocked
		Replace()
		Show(Trophy, True)
	Else
		Show(Trophy, False)
		PutBack()
	EndIf
EndFunction

; An original that the player took before is left alone, wherever it is.
Function Replace()
	If !Replaced && Original && Original.IsEnabled() && Original.GetParentCell() == GetParentCell()
		Original.Disable()
		Replaced = True
	EndIf
EndFunction

Function PutBack()
	If Replaced && Original
		Original.Enable()
		Replaced = False
	EndIf
EndFunction

Function Show(ObjectReference akWhat, Bool abShown)
	If abShown && akWhat.IsDisabled()
		akWhat.Enable()
	ElseIf !abShown && akWhat.IsEnabled()
		akWhat.Disable()
	EndIf
EndFunction

Event OnActivate(ObjectReference akActionRef)
	If akActionRef != Game.GetPlayer()
		Return
	EndIf
	If FoundHint && Source.GetStageDone(FoundStage)
		FoundHint.Show()
	ElseIf Progress
		Hint.Show(Progress.GetValue())
	Else
		Hint.Show()
	EndIf
EndEvent
