"""Exercise preview naming and download links without packaging or network access."""
import unittest
from contextlib import chdir
from pathlib import Path
from tempfile import TemporaryDirectory

import preview_release as release


class PreviewVersions(unittest.TestCase):
    def test_upgrade(self):
        versions = [release.parse_version(s) for s in
                    ("VN-12", "VN-13", "VN-13-1", "VN-13-2", "VN-13-10", "VN-14")]
        self.assertEqual(versions, sorted(versions))
        codes = [v.android_code for v in versions]
        self.assertEqual(codes, sorted(set(codes)))
        self.assertEqual(codes[:2], [12, 13])
        self.assertEqual(versions[2].android_name, "0.13.1-preview")
        for name in ("VN-13-0", "VN-13-01", "VN-13-1000", "VN-013", "VN-13-1/.."):
            with self.assertRaises(ValueError):
                release.parse_version(name)

    def test_patch_preserves_links(self):
        text = "**VN-13 · Bản thử nghiệm**\n<!-- previews:start -->\n<!-- previews:end -->"
        with TemporaryDirectory() as temp, chdir(temp):
            for name in ("VN-13", "VN-13-1", "VN-14"):
                folder = Path("Releases", name)
                folder.mkdir(parents=True)
                for file in release.NAMES:
                    (folder / file).write_bytes(bytes(2048))
                text = release.render(text)
                self.assertTrue(text.startswith("**" + name + " ·"))
                self.assertEqual(text.count("Mới nhất"), 1)
                self.assertIn(f"({folder.as_posix()}/) · Mới nhất", text)
                self.assertEqual(text, release.render(text))
            for file in release.NAMES:
                for tag in ("vn13-preview-1", "vn13-1-preview-1", "vn14-preview-1"):
                    self.assertEqual(text.count(f"/download/{tag}/{file}"), 1)


if __name__ == "__main__":
    unittest.main()
