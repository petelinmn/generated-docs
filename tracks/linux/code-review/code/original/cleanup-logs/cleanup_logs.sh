#!/bin/bash
LOG_DIR=$1
DAYS=7

cd $LOG_DIR
for f in $(ls *.log); do
  if [ $(find $f -mtime +$DAYS) ]; then
    rm $f
  fi
done

rm -rf $LOG_DIR/tmp/*
