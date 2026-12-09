#!/bin/bash
# Build script for .NET version (Windows) of Securitas Contact Finder

set -e

PROJECT_DIR="/home/bender/Descargas/paginas_amarillas_securitas"
echo "====================================="
echo "   Building .NET Version (Windows)"
echo "====================================="

# Determine architecture
if [ -z "$RID" ]; then
    RID="win-x64"
    echo "Compilando .NET para $RID (predeterminado)"
else
    echo "Compilando .NET para $RID"
fi

# Publish as self-contained executable
echo "Publicando aplicación .NET..."
dotnet publish "$PROJECT_DIR/dotnet/PoliciaContactos.csproj" \
    -c Release \
    -r "$RID" \
    --self-contained true \
    --framework net10.0 \
    -o "$PROJECT_DIR/windows" 2>&1

echo ""
echo "✓ .NET compilado exitosamente"
echo "✓ Ejecutable creado en: $PROJECT_DIR/windows/"
echo "✓ Archivo: $PROJECT_DIR/windows/PoliciaContactos.exe"
echo ""
echo "Uso en Windows:"
echo "  .\\PoliciaContactos.exe --help"
echo "  O desde PowerShell: .\\PoliciaContactos.exe search \"Securitas\""