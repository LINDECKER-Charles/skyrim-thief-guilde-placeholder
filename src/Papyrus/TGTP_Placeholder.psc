ScriptName TGTP_Placeholder Extends ObjectReference
{Glass cast of one trophy of the Thieves Guild: shown until the trophy is on its shelf, and tells where to look for it.}

ObjectReference Property Original Auto
{Object of the base game, which its quest enables on the shelf. None while it is out of memory: the pitcher is not persistent without the Unofficial Patch.}
ObjectReference Property Trophy Auto
{Copy that nobody can take, shown in place of the original. None when the original does the job by itself.}
ObjectReference Property Loan Auto
{Copy that the player can take, a TGTP_Loan. None when the base game gives no item to take.}
ObjectReference Property Slot Auto
{Glass cast left by a trophy that the player took: gives it its place back. None without Loan.}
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
GlobalVariable Property ShowHints Auto
{0: the message tells neither the quest nor the place.}
Message Property HintsOff Auto

; We hold the trophy: the original stood on its shelf and gave way to our copies, or the player brought it back. Whatever happens, it is either here or with the
; player, never both.
Bool Replaced = False
; The player took it from us, and did not bring it back.
Bool Lent = False
; The player had taken the original itself, then brought it back to us: only the item remains.
Bool Gone = False

; For a save made by version 1.0, which had none of these. aiIndex is the place of the trophy in the catalogue.
Function Complete(Int aiIndex)
	If !ShowHints
		ShowHints = TGTP_Room.Ours(0x807) as GlobalVariable
		HintsOff = TGTP_Room.Ours(0x808) as Message
	EndIf
	; The stolen items alone have a stage of their own once found, and a copy.
	If !Loan && Trophy && FoundStage != 0
		Loan = TGTP_Room.Ours(0x8E0 + aiIndex) as ObjectReference
		Slot = TGTP_Room.Ours(0x920 + aiIndex) as ObjectReference
	EndIf
EndFunction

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
	If Loan && Slot
		TGTP_Room.Bring(Loan, Self, akAnchor)
		TGTP_Room.Bring(Slot, Self, akAnchor)
	EndIf
EndFunction

Bool Function IsEarned()
	Return Replaced || Lent || Source.GetStageDone(EarnedStage) || (Original && Original.IsEnabled())
EndFunction

; Only while the Cistern is loaded: the cells of the objects are compared. aiRule is the value of TGTP_LockTrophies.
Function Refresh(Int aiRule)
	Bool Earned = IsEarned()
	Show(Self, !Earned)
	If !Trophy
		Return
	EndIf
	If !Earned || aiRule == 2
		ShowOnly(None)
		GiveUp()
		Return
	EndIf
	Replace()
	Bool Free = Loan && Slot && aiRule == 0
	If Lent || (Free && !Replaced)
		; With the player, or taken before this mod came: the shelf has room for it.
		ShowOnly(Slot)
	ElseIf Free
		ShowOnly(Loan)
	Else
		ShowOnly(Trophy)
	EndIf
EndFunction

; At most one of ours at a time.
Function ShowOnly(ObjectReference akWhich)
	Show(Trophy, akWhich == Trophy)
	If Loan && Slot
		Show(Loan, akWhich == Loan)
		Show(Slot, akWhich == Slot)
	EndIf
EndFunction

; What the player carries once the trophy is taken.
Form Function Item()
	Return (Loan as TGTP_Loan).Item
EndFunction

; The state changes first: a second click finds nothing left to take, or to bring.
Function Lend(ObjectReference akTo)
	If Replaced
		Replaced = False
		Lent = True
		ShowOnly(Slot)
		akTo.AddItem(Item(), 1)
	EndIf
EndFunction

Bool Function TakeBack(ObjectReference akFrom)
	If Replaced
		Return True
	EndIf
	If akFrom.GetItemCount(Item()) < 1
		Return False
	EndIf
	Gone = Gone || !Lent
	Replaced = True
	Lent = False
	akFrom.RemoveItem(Item(), 1, True)
	Return True
EndFunction

; An original that the player took before is left alone, wherever it is.
Function Replace()
	If !Replaced && Original && Original.IsEnabled() && Original.GetParentCell() == GetParentCell()
		Original.Disable()
		Replaced = True
	EndIf
EndFunction

; The mod is about to be removed: the shelf is the one of the base game again.
Function GiveUp()
	If Replaced && Gone
		Replaced = False
		Game.GetPlayer().AddItem(Item(), 1)
	ElseIf Replaced && Original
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
	If ShowHints && ShowHints.GetValue() == 0.0
		HintsOff.Show()
	ElseIf FoundHint && Source.GetStageDone(FoundStage)
		FoundHint.Show()
	ElseIf Progress
		Hint.Show(Progress.GetValue())
	Else
		Hint.Show()
	EndIf
EndEvent
