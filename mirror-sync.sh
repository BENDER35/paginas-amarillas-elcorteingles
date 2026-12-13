#!/bin/bash
# Mirror sync script for Paginas Amarillas El Corte Inglés
# Sincroniza automáticamente entre GitHub y GitLab
#
# CONFIGURATION:
# 1. Create a project on GitLab: https://gitlab.com/projects/new
# 2. Add your GitLab personal access token as environment variable: GITLAB_TOKEN
# 3. Or update the GITLAB_REMOTE_URL variable below
#
# Ejemplo de token: export GITLAB_TOKEN="tu_token_aqui"

set -e

# Configuration
MI_DIR="/home/bender/Descargas/paginas_amarillas_elcorteingles"
MI_REPO="paginas_amarillas_elcorteingles"
GITHUB_REMOTE="origin"
GITLAB_REMOTE="gitlab"

# GitLab remote URL - actualízalo con tu URL de GitLab
# Formato: https://gitlab.com/USUARIO/paginas-amarillas-elcorteingles.git
# O usa token: https://oauthm TU_TOKEN:@gitlab.com/USUARIO/paginas-amarillas-elcorteingles.git
GITLAB_REMOTE_URL="https://gitlab.com/BENDER35/paginas-amarillas-elcorteingles.git"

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
    if [ -n "$GITLAB_TOKEN" ]; then
        GITLAB_URL="https://oauth2:${GITLAB_TOKEN}@gitlab.com/BENDER35/paginas-amarillas-elcorteingles.git"
        git remote add $GITLAB_REMOTE "$GITLAB_URL"
    else
        git remote add $GITLAB_REMOTE "$GITLAB_REMOTE_URL"
        echo "AVISO: Remote de GitLab añadido con URL por defecto."
        echo "Para usar autenticación, define la variable de entorno GITLAB_TOKEN:"
        echo "  export GITLAB_TOKEN='tu_token_personal_access_token'"
    fi
fi

# Fetch from both remotes
echo "Fetching from GitHub..."
git fetch $GITHUB_REMOTE 2>&1 || echo "Nota: No se pudo hacer fetch a GitHub"

echo "Fetching from GitLab..."
git fetch $GITLAB_REMOTE 2>&1 || echo "Nota: No se pudo hacer fetch a GitLab"

# Check for differences and sync
# Push GitHub -> GitLab if GitLab is behind
echo ""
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
echo ""
echo "Resumen:"
echo "- GitHub: https://github.com/BENDER35/paginas-amarillas-elcorteingles"
echo "- GitLab: $GITLAB_REMOTE_URL (añade GITLAB_TOKEN para autenticación)"