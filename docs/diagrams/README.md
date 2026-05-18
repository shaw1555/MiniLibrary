# Diagram assets

| Folder | Contents |
|--------|----------|
| `mermaid/` | Source `.mmd` files (edit these) |
| `png/` | Exported PNG images |

## Regenerate all PNGs

Requires [Node.js](https://nodejs.org/).

```powershell
cd docs/diagrams/mermaid
foreach ($f in Get-ChildItem *.mmd) {
  npx --yes @mermaid-js/mermaid-cli -i $f.FullName -o "..\png\$($f.BaseName).png" -b transparent
}
```

## Files

| PNG | Description |
|-----|-------------|
| `01-layer-architecture.png` | Domain, Application, Infrastructure |
| `02-domain-model.png` | Entities and value objects |
| `03-bounded-context.png` | Library lending context |
| `04-lendcopy-sequence.png` | Lend use case flow |
| `05-copy-lifecycle.png` | Available / on loan states |
| `06-persistence.png` | Database tables |
| `07-deployment.png` | CLI and storage |
