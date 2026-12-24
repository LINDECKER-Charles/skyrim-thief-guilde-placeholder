"""Checks, then adds the archive of a release to the Nexus Mods file of the mod.

`check` reads the declaration (`release/nexus.json`) and the changes of a version, offline: CI runs it on every build,
so a version that Nexus would refuse fails on its pull request. `publish` adds the archive of the GitHub release, which
the workflow `nexus.yml` downloads. The API key only comes from the environment (`NEXUS_API_KEY`): never as an argument,
never written, never printed."""

import argparse
import os
import sys
import time
from pathlib import Path

from .api import NexusApi
from .changelog import changes_of, read_changelog
from .declaration import read_declaration
from .publisher import NexusPlan, publish
from .transport import Session, Storage
from .versions import release_version

API_KEY_VARIABLE = "NEXUS_API_KEY"


def parse_arguments(argv):
    parser = argparse.ArgumentParser(prog="python -m release.nexus",
                                     description="Publication d'une release sur Nexus Mods.")
    commands = parser.add_subparsers(dest="command", required=True)
    check = commands.add_parser("check", help="vérifie la fiche Nexus et les nouveautés d'une version, sans réseau")
    send = commands.add_parser("publish", help="ajoute l'archive d'une version au fichier Nexus Mods")
    for command in (check, send):
        command.add_argument("--version", required=True, help="version du mod (ModVersion.Current)")
    send.add_argument("--archive", required=True, type=Path, help="archive de cette version, prise sur sa release")
    return parser.parse_args(argv)


def verified_archive(path, expected_name):
    if path.is_symlink() or not path.is_file() or path.stat().st_size == 0:
        raise ValueError(f"L'archive {path} n'est pas un fichier ordinaire non vide.")
    if path.name != expected_name:
        raise ValueError(f"L'archive de cette version s'appelle {expected_name}, pas {path.name}.")
    return path


def connect_to_nexus(api_key):
    return NexusApi(Session(api_key), Storage())


def main(argv=None, environ=os.environ, connect=connect_to_nexus, wait=time.sleep):
    options = parse_arguments(argv)
    try:
        version, declaration, changes = release_version(options.version), read_declaration(), read_changelog()
        name, count = declaration.archive_name_of(version), len(changes_of(changes, version))
        print(f"Nexus Mods : « {declaration.display_name} » {version} ({name}), {count} changement(s), fichier "
              f"{declaration.file_id} de {declaration.page}.")
        if options.command == "publish":
            archive = verified_archive(options.archive, name)
            api = connect(environ.get(API_KEY_VARIABLE, ""))
            publish(api, NexusPlan(declaration, version, archive, changes), print, wait)
    except (OSError, ValueError, TypeError, KeyError) as error:
        print(f"Publication Nexus Mods refusée : {error}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
