#!/bin/bash
# Mirror sync script for Paginas Amarillas El Corte Inglés
# Sincroniza automáticamente entre GitHub y GitLab

set -e

# Configuration
MI_DIR="/home/bender/Descargas/paginas_amarillas_elcorteingles"
MI_REPO="paginas_amarillas_elcorteingles"
GITHUB_REMOTE="origin"
GITLAB_REMOTE="gitlab"

echo "=== Sincronizador de Mirror para Páginas Amarillas ==="
echo ""

# Verificar que estamos en el directorio correcto
cd "$MI_DIR" || { echo "Error: No se puede cambiar al directorio $MI_DIR"; exit 1; }

# Añadir remote de GitHub si no existe
if ! git remote | grep -q "$GITHUB_REMOTE"; then
    echo "Añadiendo remote de GitHub..."
    git remote add $GITHUB_REMOTE "https://github.com/BENDER35/paginas-amarillas-elcorteingles.git"
fi

# Añadir remote de GitLab si no existe
if ! git remote | grep -q "$GITLAB_REMOTE"; then
    echo "Añadiendo remote de GitLab..."
    echo "Por favor, crea el repositorio en GitLab primero:"
    echo "  https://gitlab.com/projects/new"
    echo "  Nombre: paginas-amarillas-elcorteingles"
    echo "  Luego ejecuta: git remote add gitlab https://gitlab.com/TU_USUARIO/paginas-amarillas-elcorteingles.git"
    exit 1
fi

# Fetch from both remotes
echo "Fetching from GitHub..."
git fetch $GITHUB_REMOTE

echo "Fetching from GitLab..."
git fetch $GITLAB_REMOTE

# Check for differences and sync
# Push GitHub -> GitLab if GitLab is behind
echo "Checking for updates..."

# Sync GitHub to GitLab
if git log --oneline $GITLAB_REMOTE/master..$GITHUB_REMOTE/master 2>/dev/null | grep -q .; then
    echo "Hay nuevos commits en GitHub. Sincronizando GitLab..."
    git push $GITLAB_REMOTE master 2>&1 || echo "Nota: No se pudo push a GitLab. Verifica que el repositorio exista y tengas permisos."
fi

# Sync GitLab to GitHub
if git log --oneline $GITHUB_REMOTE/master..$GITLAB_REMOTE/master 2>/dev/null | grep -q .; then
    echo "Hay nuevos commits en GitLab. Sincronizando GitHub..."
    git push $GITHUB_REMOTE master 2>&1 || echo "Nota: No se pudo push a GitHub. Verifica tu token de acceso."
fi

echo ""
echo "=== Sincronización completada ==="