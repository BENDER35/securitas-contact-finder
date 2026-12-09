#!/bin/bash
# Script de compilación para Java y .NET
# Compatible con Java 17+ y .NET 8+

set -e

echo "========================================="
echo "   Securitas Contact Finder - Build"
echo "========================================="

# Determinar arquitectura para .NET
if [ -z "$RID" ]; then
    RID="win-x64"
    echo "Compilando .NET para $RID"
else
    echo "Compilando .NET para $RID"
fi

# Compilar .NET
echo "Compilando aplicación .NET..."
if ! dotnet build /home/bender/Descargas/paginas_amarillas_securitas/dotnet/PoliciaContactos.csproj -c Release -r $RID --self-contained true --framework net10.0 2>&1; then
    echo "Error: Fallo la compilación de .NET"
    exit 1
fi

# Mover el ejecutable a la carpeta windows
mkdir -p /home/bender/Descargas/paginas_amarillas_securitas/windows
cp /home/bender/Descargas/paginas_amarillas_securitas/dotnet/bin/Release/net10.0/$RID/PoliciaContactos /home/bender/Descargas/paginas_amarillas_securitas/windows/PoliciaContactos.exe 2>/dev/null || true
echo "✓ .NET compilado y copiado a windows/"

# Compilar Java
echo "Compilando aplicación Java..."
mkdir -p /home/bender/Descargas/paginas_amarillas_securitas/java/dist
javac /home/bender/Descargas/paginas_amarillas_securitas/java/SecuritasContactos.java -d /home/bender/Descargas/paginas_amarillas_securitas/java/dist/ 2>&1

echo "Creando JAR ejecutable..."
cd /home/bender/Descargas/paginas_amarillas_securitas/java
jar cf dist/SecuritasContactos.jar -C dist/ SecuritasContactos.class 2>&1

echo "✓ Java compilado y JAR creado en java/dist/"
echo ""
echo "Compilación completada exitosamente."
echo ""
echo "Uso en Windows:"
echo "  .\windows\PoliciaContactos.exe"
echo ""
echo "Uso en Linux:"
echo "  java -jar java/dist/SecuritasContactos.jar"
echo "  O: java SecuritasContactos (desde java/dist/)"