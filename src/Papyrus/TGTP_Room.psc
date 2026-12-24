ScriptName TGTP_Room Hidden
{Puts an object of ours at the place of another one, and keeps it there.}

; akPlace may be disabled, or stand in our own room at the coordinates it has in the Cistern: only its numbers are read. The move itself always aims at akAnchor.
Function Bring(ObjectReference akWhat, ObjectReference akPlace, ObjectReference akAnchor) Global
	Float X = akPlace.GetPositionX()
	Float Y = akPlace.GetPositionY()
	Float Z = akPlace.GetPositionZ()
	Float AngleX = akPlace.GetAngleX()
	Float AngleY = akPlace.GetAngleY()
	Float AngleZ = akPlace.GetAngleZ()

	; A cell out of memory may be told as None: that is not "the same one".
	Cell Here = akWhat.GetParentCell()
	Bool Same = Here && Here == akAnchor.GetParentCell()
	Same = Same && Near(akWhat.GetPositionX(), X) && Near(akWhat.GetPositionY(), Y) && Near(akWhat.GetPositionZ(), Z)
	Same = Same && Near(akWhat.GetAngleX(), AngleX) && Near(akWhat.GetAngleY(), AngleY) && Near(akWhat.GetAngleZ(), AngleZ)
	If !Same
		akWhat.MoveTo(akAnchor, X - akAnchor.GetPositionX(), Y - akAnchor.GetPositionY(), Z - akAnchor.GetPositionZ(), False)
		akWhat.SetAngle(AngleX, AngleY, AngleZ)
	EndIf
EndFunction

; A record of this plugin, by its number in it. A save made before the record existed may keep empty the property that names it.
Form Function Ours(Int aiNumber) Global
	Return Game.GetFormFromFile(aiNumber, "ThievesGuildTrophyPlaceholders.esp")
EndFunction

; Our copies have the model of the object in the hand: without this, a blow would knock them off the shelf.
Function Hold(ObjectReference akWhat) Global
	If akWhat.Is3DLoaded()
		akWhat.SetMotionType(akWhat.Motion_Keyframed, True)
	EndIf
EndFunction

Bool Function Near(Float afOne, Float afOther) Global
	Return Math.abs(afOne - afOther) < 0.1
EndFunction
