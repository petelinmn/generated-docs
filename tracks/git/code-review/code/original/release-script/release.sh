#!/bin/bash
VERSION=$1
git pull
git tag v$VERSION
git push -f origin HEAD
git push origin --tags
echo "released $VERSION"
