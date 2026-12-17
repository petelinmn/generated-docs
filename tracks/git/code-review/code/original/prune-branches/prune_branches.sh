#!/bin/bash
for b in $(git branch --merged | grep -v main); do
  echo "deleting $b"
  if [ "$1" != "--dry-run" ]; then
    git branch -D $b
  fi
  git push origin --delete $b
done
