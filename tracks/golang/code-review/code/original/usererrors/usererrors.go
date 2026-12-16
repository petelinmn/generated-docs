package usererrors

import (
	"errors"
	"fmt"
)

var ErrNotFound = errors.New("not found")

type ValidationError struct{ Field string }

func (e *ValidationError) Error() string { return "invalid " + e.Field }

func Find(users map[int]string, id int) (string, error) {
	name, ok := users[id]
	if !ok {
		return "", fmt.Errorf("user %d: %v", id, ErrNotFound)
	}
	return name, nil
}

func Validate(name string) error {
	var problem *ValidationError
	if name == "" {
		problem = &ValidationError{Field: "name"}
	}
	return problem
}

func Status(err error) int {
	if err == ErrNotFound {
		return 404
	}
	if _, ok := err.(*ValidationError); ok {
		return 400
	}
	if err != nil {
		return 500
	}
	return 200
}
