"""The Nexus Mods file that releases are added to, declared in `release/nexus.json`.

`modId` and `fileId` are the numeric identifiers of the *Advanced* tab of the file: `modId` is not the number in the
page address. `archiveName` only knows `{version}`. `description` names, relative to the repository, the text shown
under the file."""

import json
import re
from dataclasses import dataclass
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
DECLARATION = ROOT / "release/nexus.json"
FIELDS = frozenset({"page", "modId", "fileId", "displayName", "archiveName", "description"})
NEXUS_ID = re.compile(r"[1-9][0-9]{0,19}")
PAGE = re.compile(r"https://www\.nexusmods\.com/skyrimspecialedition/mods/[1-9][0-9]*")
ARCHIVE_NAME = re.compile(r"[A-Za-z0-9][A-Za-z0-9._+-]*\.zip")
# Limits of the upload form: beyond them, the version would be refused once the archive is sent.
MAX_DESCRIPTION_LENGTH = 255
DISPLAY_NAME = re.compile(r"[A-Za-z0-9 _'().-]{1,50}")
# A version of the usual shape, to try the template as soon as it is read.
SAMPLE_VERSION = "1.0.0"


@dataclass(frozen=True)
class NexusDeclaration:
    page: str
    mod_id: str
    file_id: str
    display_name: str
    archive_name: str
    description: str

    def archive_name_of(self, version):
        name = self.archive_name.format(version=version)
        if not ARCHIVE_NAME.fullmatch(name):
            raise ValueError(f"Nom d'archive refusé : {name}")
        return name


def read_declaration(path=DECLARATION, root=ROOT):
    data = json.loads(Path(path).read_text(encoding="utf-8"))
    if not isinstance(data, dict) or set(data) != FIELDS or not all(isinstance(value, str) for value in data.values()):
        raise ValueError(f"La fiche Nexus déclare exactement, en texte : {', '.join(sorted(FIELDS))}.")
    if not PAGE.fullmatch(data["page"]):
        raise ValueError("La page du mod doit être une adresse www.nexusmods.com/skyrimspecialedition/mods/.")
    if not NEXUS_ID.fullmatch(data["modId"]) or not NEXUS_ID.fullmatch(data["fileId"]):
        raise ValueError("modId et fileId sont les identifiants numériques de l'onglet Advanced du fichier.")
    if not DISPLAY_NAME.fullmatch(data["displayName"]):
        raise ValueError(f"Nom de fichier Nexus refusé : {data['displayName']} (1 à 50 lettres, chiffres, espaces et "
                         "_ ' ( ) . -).")
    declaration = NexusDeclaration(data["page"], data["modId"], data["fileId"], data["displayName"],
                                   data["archiveName"], description_of(Path(root), data["description"]))
    try:
        declaration.archive_name_of(SAMPLE_VERSION)
    except (KeyError, IndexError) as error:
        raise ValueError(f"Gabarit du nom d'archive refusé : {error}") from None
    return declaration


def description_of(root, relative):
    """The text of a file of the repository, never of one outside it."""
    base = root.resolve()
    path = (base / relative).resolve()
    if not path.is_relative_to(base) or not path.is_file():
        raise ValueError(f"Description introuvable dans le dépôt : {relative}")
    text = path.read_text(encoding="utf-8").strip()
    if not 0 < len(text) <= MAX_DESCRIPTION_LENGTH:
        raise ValueError(f"La description du fichier doit tenir en 1 à {MAX_DESCRIPTION_LENGTH} caractères.")
    return text
