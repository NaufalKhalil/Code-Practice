import os
from pathlib import Path

# Konfigurasi nama file output
OUTPUT_FILE = "project_summary.md"

# Folder dan ekstensi yang diabaikan (mengikuti pola .gitignore & build)
IGNORE_DIRS = {
    "build", ".git", ".vs", ".vscode", ".idea", 
    "out", "bin", "obj", "__pycache__", "node_modules" , "Prompt", "project_summary.md", "dokumentasi.py"
}
IGNORE_EXTENSIONS = {
    ".exe", ".dll", ".obj", ".pdb", ".ilk", ".exp", ".lib",
    ".png", ".jpg", ".jpeg", ".ico", ".gif", ".zip", ".7z",
    ".bin", ".dat", ".db", ".sqlite"
}
IGNORE_FILES = {OUTPUT_FILE, "export_code.py"}

# Pemetaan ekstensi ke syntax highlighting Markdown
LANG_MAP = {
    ".cpp": "cpp", ".cc": "cpp", ".cxx": "cpp",
    ".h": "cpp", ".hpp": "cpp", ".hxx": "cpp",
    ".c": "c",
    ".cmake": "cmake",
    ".json": "json",
    ".xml": "xml", ".manifest": "xml",
    ".py": "python",
    ".ps1": "powershell", ".bat": "bat",
    ".md": "markdown",
    ".txt": "text",
    ".gitignore": "text",
    ".rc": "cpp"
}

def get_language(file_path: Path) -> str:
    if file_path.name == "CMakeLists.txt":
        return "cmake"
    return LANG_MAP.get(file_path.suffix.lower(), "")

def generate_tree(root_dir: Path) -> str:
    tree_lines = [f"{root_dir.name}/"]
    
    def walk(current_path: Path, prefix: str = ""):
        items = sorted(
            [p for p in current_path.iterdir() 
             if p.name not in IGNORE_DIRS and p.name not in IGNORE_FILES],
            key=lambda x: (x.is_file(), x.name.lower())
        )
        for idx, item in enumerate(items):
            if item.is_file() and item.suffix.lower() in IGNORE_EXTENSIONS:
                continue
            is_last = idx == len(items) - 1
            connector = "└── " if is_last else "├── "
            tree_lines.append(f"{prefix}{connector}{item.name}{'/' if item.is_dir() else ''}")
            if item.is_dir():
                extension = "    " if is_last else "│   "
                walk(item, prefix + extension)

    walk(root_dir)
    return "\n".join(tree_lines)

def export_project():
    root_dir = Path(".").resolve()
    files_to_include = []

    for dirpath, dirnames, filenames in os.walk(root_dir):
        # Filter folder yang diabaikan agar os.walk tidak masuk ke dalamnya
        dirnames[:] = sorted([d for d in dirnames if d not in IGNORE_DIRS])
        
        for filename in sorted(filenames):
            if filename in IGNORE_FILES:
                continue
            file_path = Path(dirpath) / filename
            if file_path.suffix.lower() in IGNORE_EXTENSIONS:
                continue
            files_to_include.append(file_path)

    with open(OUTPUT_FILE, "w", encoding="utf-8") as md:
        md.write(f"# Dokumentasi & Kode Sumber: {root_dir.name}\n\n")
        
        # 1. Bagian Struktur Folder
        md.write("## 1. Struktur Proyek\n\n```text\n")
        md.write(generate_tree(root_dir))
        md.write("\n```\n\n")

        # 2. Bagian Isi File & Kode
        md.write("## 2. Isi File & Kode Sumber\n\n")
        for file_path in files_to_include:
            rel_path = file_path.relative_to(root_dir).as_posix()
            lang = get_language(file_path)
            
            md.write(f"### `{rel_path}`\n\n")
            try:
                content = file_path.read_text(encoding="utf-8")
                # Gunakan 4 backtick jika isi file mengandung 3 backtick (seperti file .md)
                fence = "````" if "```" in content else "```"
                md.write(f"{fence}{lang}\n{content}\n{fence}\n\n")
            except UnicodeDecodeError:
                md.write("*[File biner atau encoding tidak didukung dilewati]*\n\n")

    print(f"Berhasil! {len(files_to_include)} file dirangkum ke '{OUTPUT_FILE}'.")

if __name__ == "__main__":
    export_project()
