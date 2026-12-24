"""The declared Nexus file names the archive of a release and only carries what the upload form accepts."""

import json
import tempfile
import unittest
from pathlib import Path

from release.nexus.declaration import DECLARATION, read_declaration

# Nexus numbers a mod across games: the game in the high 32 bits, the number of the page address in the low ones.
SKYRIM_SE_GAME_ID = 1704


class DeclarationTests(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.folder = Path(temporary.name)
        self.shipped = json.loads(DECLARATION.read_text(encoding="utf-8"))
        self.description = self.folder / self.shipped["description"]
        self.description.parent.mkdir(parents=True)
        self.description.write_text("Whole mod.\n", encoding="utf-8")

    def declare(self, **changes):
        path = self.folder / "nexus.json"
        path.write_text(json.dumps({**self.shipped, **changes}), encoding="utf-8")
        return read_declaration(path, self.folder)

    def assert_refused(self, **changes):
        with self.subTest(changes), self.assertRaises(ValueError):
            self.declare(**changes)

    def test_the_shipped_declaration_names_the_page_and_the_archive_of_the_mod(self):
        shipped = read_declaration()
        number = int(shipped.page.rsplit("/", 1)[1])
        self.assertEqual(int(shipped.mod_id), (SKYRIM_SE_GAME_ID << 32) + number)
        self.assertEqual(shipped.display_name, "Thieves Guild Trophy Placeholders")
        self.assertEqual(shipped.archive_name_of("1.2.0"), "ThievesGuildTrophyPlaceholders-1.2.0.zip")
        self.assertTrue(shipped.description)

    def test_reads_the_description_of_the_file(self):
        self.assertEqual(self.declare().description, "Whole mod.")

    def test_refuses_what_nexus_would_refuse_once_the_archive_is_sent(self):
        for name in ("", "x" * 51, "Trophies: glass", "Trophies — glass"):
            self.assert_refused(displayName=name)
        for text in ("", "x" * 256):
            self.description.write_text(text, encoding="utf-8")
            self.assert_refused()

    def test_refuses_a_page_of_another_game_and_identifiers_that_are_not_nexus_ones(self):
        for page in ("https://example.test/mods/1", "https://www.nexusmods.com/skyrim/mods/1"):
            self.assert_refused(page=page)
        for value in ("0", "12a", 22, None):
            self.assert_refused(modId=value)
            self.assert_refused(fileId=value)

    def test_refuses_unknown_fields_and_templates(self):
        self.assert_refused(extra="x")
        for template in ("../{version}.zip", "{build}.zip", "{0}.zip", "{"):
            self.assert_refused(archiveName=template)

    def test_refuses_a_description_outside_the_repository(self):
        outside = self.folder.parent / f"{self.folder.name}-outside.txt"
        outside.write_text("outside", encoding="utf-8")
        self.addCleanup(outside.unlink)
        for path in (f"../{outside.name}", str(outside), "docs/nexus/missing.txt"):
            self.assert_refused(description=path)


if __name__ == "__main__":
    unittest.main()
