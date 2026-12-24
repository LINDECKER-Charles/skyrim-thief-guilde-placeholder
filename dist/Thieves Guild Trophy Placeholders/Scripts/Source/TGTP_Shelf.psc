ScriptName TGTP_Shelf Extends Quest
{Owns the placeholders: brings them to the shelves of the Cistern, then keeps them in step with the quests while the player is there.}

TGTP_Placeholder[] Property Placeholders Auto
ObjectReference Property Watcher Auto
{Our marker in the Cistern: tells when the player comes in.}
ObjectReference Property Anchor Auto
{Marker of the base game next to the shelves, always enabled.}
GlobalVariable Property LockTrophies Auto
{1: a trophy given to the Guild stays on its shelf. 0: it can be taken, then brought back. 2: the shelves of the base game, before the mod is removed.}
Quest Property Menu Auto
{Page of the mod in the menu of SkyUI. It does nothing without SkyUI.}

; Seconds between two looks at the quests: Delvin or Vex may be met in the Cistern itself.
Float Property Interval = 5.0 AutoReadOnly

Event OnInit()
	Settle()
EndEvent

; Everything starts in a room of our own that no player sees, so that the plugin does not edit the Cistern. Run again after each load: another mod may have moved
; the shelves since, and what is already in place stays.
Function Settle()
	If !Menu
		Menu = TGTP_Room.Ours(0x80A) as Quest
	EndIf
	TGTP_Room.Bring(Watcher, Anchor, Anchor)
	Int Index = Placeholders.Length
	While Index > 0
		Index -= 1
		Placeholders[Index].Complete(Index)
		Placeholders[Index].Settle(Anchor)
	EndWhile
	Watch()
EndFunction

Function Watch()
	RegisterForSingleUpdate(0.1)
EndFunction

Event OnUpdate()
	Cell Cistern = Watcher.GetParentCell()
	If Cistern && Cistern.IsAttached()
		Refresh()
		RegisterForSingleUpdate(Interval)
	EndIf
EndEvent

Function Refresh()
	Int Rule = LockTrophies.GetValueInt()
	Int Index = Placeholders.Length
	While Index > 0
		Index -= 1
		Placeholders[Index].Refresh(Rule)
	EndWhile
EndFunction
