#!/bin/bash
# Build script for Java version of Securitas Contact Finder

set -e

PROJECT_DIR="/home/bender/Descargas/paginas_amarillas_securitas"
echo "====================================="
echo "   Building Java Version"
echo "====================================="

# Create dist directory
mkdir -p "$PROJECT_DIR/java/dist"

# Compile Java source
echo "Compilando SecuritasContactos.java..."
javac "$PROJECT_DIR/java/SecuritasContactos.java" -d "$PROJECT_DIR/java/dist/" 2>&1

# Create JAR file
echo "Creando JAR ejecutable..."
cd "$PROJECT_DIR/java"
jar cf dist/SecuritasContactos.jar -C dist/ SecuritasContactos.class 2>&1

echo ""
echo "✓ Java compilado exitosamente"
echo "✓ JAR creado en: $PROJECT_DIR/java/dist/SecuritasContactos.jar"
echo ""
echo "Uso:"
echo "  java -jar $PROJECT_DIR/java/dist/SecuritasContactos.jar --help"
echo "  O desde Linux: $PROJECT_DIR/linux/prosegur-contact-finder --help"