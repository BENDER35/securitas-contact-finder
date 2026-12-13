#!/bin/bash
# Bidirectional mirror sync script for Securitas Contact Finder
# Synchronizes changes between GitHub and GitLab

set -e

PROJECT_DIR="/home/bender/Descargas/paginas_amarillas_securitas"
GITLAB_REMOTE="gitlab"
GITHUB_REMOTE="origin"

echo "====================================="
echo "   Securitas Contact Finder - Mirror Sync"
echo "====================================="

cd "$PROJECT_DIR"

# Fetch from both remotes
echo "Fetching from GitLab..."
git fetch "$GITLAB_REMOTE" 2>&1 || echo "Warning: Could not fetch from GitLab"

echo "Fetching from GitHub..."
git fetch "$GITHUB_REMOTE" 2>&1 || echo "Warning: Could not fetch from GitHub"

# Get the latest commit from each remote
LABELATEST=$(git rev-parse "$GITLAB_REMOTE/master" 2>/dev/null || echo "0000000000000000000000000000000000000000")
GITHUBLATEST=$(git rev-parse "$GITHUB_REMOTE/master" 2>/dev/null || echo "0000000000000000000000000000000000000000")
LOCALlatest=$(git rev-parse HEAD)

echo "GitLab latest: $LABELATEST"
echo "GitHub latest: $GITHUBLATEST"
echo "Local latest:  $LOCALlatest"

# Determine which is newest and merge/sync
if [ "$LABELATEST" != "$LOCALlatest" ] && [ "$LABELATEST" != "$GITHUBLATEST" ]; then
    echo "GitLab has new changes, merging..."
    git merge "$GITLAB_REMOTE/master" 2>&1 || echo "Warning: Merge conflict on GitLab changes"
fi

if [ "$GITHUBLATEST" != "$LOCALlatest" ] && [ "$GITHUBLATEST" != "$LABELATEST" ]; then
    echo "GitHub has new changes, merging..."
    git merge "$GITHUB_REMOTE/master" 2>&1 || echo "Warning: Merge conflict on GitHub changes"
fi

# Push to both remotes
echo "Pushing to GitLab..."
git push "$GITLAB_REMOTE" master 2>&1 || echo "Warning: Could not push to GitLab"

echo "Pushing to GitHub..."
git push "$GITHUB_REMOTE" master 2>&1 || echo "Warning: Could not push to GitHub"

echo ""
echo "Sync completado."
echo ""
echo "Estados actuales:"
git log --oneline -3