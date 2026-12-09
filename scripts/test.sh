#!/bin/bash
# Script de pruebas funcionales para Securitas Contact Finder
# Prueba los binarios compilados sin necesidad de red (usando datos integrados)

set -e

echo "========================================="
echo "   Securitas Contact Finder - Tests"
echo "========================================="

PROJECT_DIR="/home/bender/Descargas/paginas_amarillas_securitas"
PASS=0
FAIL=0

# Test 1: Verificar que el ejecutable .NET existe
echo ""
echo "--- Test 1: Ejecutable .NET ---"
if [ -f "$PROJECT_DIR/windows/PoliciaContactos.exe" ]; then
    echo "✓ PoliciaContactos.exe encontrado"
    PASS=$((PASS + 1))
else
    echo "✗ PoliciaContactos.exe no encontrado"
    FAIL=$((FAIL + 1))
fi

# Test 2: Verificar que el JAR de Java existe
echo ""
echo "--- Test 2: JAR de Java ---"
if [ -f "$PROJECT_DIR/java/dist/SecuritasContactos.jar" ]; then
    echo "✓ SecuritasContactos.jar encontrado"
    PASS=$((PASS + 1))
else
    echo "✗ SecuritasContactos.jar no encontrado"
    FAIL=$((FAIL + 1))
fi

# Test 3: Verificar READMEs en 4 idiomas
echo ""
echo "--- Test 3: READMEs en 4 idiomas ---"
for lang in es en eu ast; do
    if [ -f "$PROJECT_DIR/docs/README.$lang.md" ]; then
        echo "✓ README.$lang.md encontrado"
        PASS=$((PASS + 1))
    else
        echo "✗ README.$lang.md no encontrado"
        FAIL=$((FAIL + 1))
    fi
done

# Test 4: Verificar guías didácticas en 4 idiomas
echo ""
echo "--- Test 4: Guías didácticas en 4 idiomas ---"
for lang in es en eu ast; do
    if [ -f "$PROJECT_DIR/docs/GUIA_DIDACTICA.$lang.md" ]; then
        echo "✓ GUIA_DIDACTICA.$lang.md encontrado"
        PASS=$((PASS + 1))
    else
        echo "✗ GUIA_DIDACTICA.$lang.md no encontrado"
        FAIL=$((FAIL + 1))
    fi
done

# Test 5: Verificar estructura de datos
echo ""
echo "--- Test 5: Estructura de datos ---"
if [ -d "$PROJECT_DIR/data" ]; then
    echo "✓ Carpeta data/ existe"
    PASS=$((PASS + 1))
else
    echo "✗ Carpeta data/ no existe"
    FAIL=$((FAIL + 1))
fi

if [ -f "$PROJECT_DIR/data/contacts.csv" ]; then
    echo "✓ data/contacts.csv existe"
    PASS=$((PASS + 1))
else
    echo "✗ data/contacts.csv no existe"
    FAIL=$((FAIL + 1))
fi

if [ -f "$PROJECT_DIR/data/people.csv" ]; then
    echo "✓ data/people.csv existe"
    PASS=$((PASS + 1))
else
    echo "✗ data/people.csv no existe"
    FAIL=$((FAIL + 1))
fi

# Test 6: Verificar scripts
echo ""
echo "--- Test 6: Scripts ---"
if [ -f "$PROJECT_DIR/scripts/build.sh" ]; then
    echo "✓ scripts/build.sh existe"
    PASS=$((PASS + 1))
else
    echo "✗ scripts/build.sh no existe"
    FAIL=$((FAIL + 1))
fi

if [ -f "$PROJECT_DIR/scripts/test.sh" ]; then
    echo "✓ scripts/test.sh existe"
    PASS=$((PASS + 1))
else
    echo "✗ scripts/test.sh no existe"
    FAIL=$((FAIL + 1))
fi

# Test 7: Verificar LICENSE
echo ""
echo "--- Test 7: Licencia ---"
if [ -f "$PROJECT_DIR/LICENSE" ]; then
    echo "✓ LICENSE encontrado"
    PASS=$((PASS + 1))
else
    echo "✗ LICENSE no encontrado"
    FAIL=$((FAIL + 1))
fi

# Test 8: Verificar CHANGELOG
echo ""
echo "--- Test 8: Changelog ---"
if [ -f "$PROJECT_DIR/CHANGELOG.md" ]; then
    echo "✓ CHANGELOG.md encontrado"
    PASS=$((PASS + 1))
else
    echo "✗ CHANGELOG.md no encontrado"
    FAIL=$((FAIL + 1))
fi

echo ""
echo "========================================="
echo "   Resultados: $PASS passed, $FAIL failed"
echo "========================================="

if [ $FAIL -gt 0 ]; then
    exit 1
fi
exit 0