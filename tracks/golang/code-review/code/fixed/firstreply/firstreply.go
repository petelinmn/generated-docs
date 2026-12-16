package firstreply

import (
	"context"
	"errors"
)

type Replica func(ctx context.Context) (string, error)

func First(ctx context.Context, replicas []Replica) (string, error) {
	if len(replicas) == 0 {
		return "", errors.New("no replicas")
	}
	ctx, cancel := context.WithCancel(ctx)
	defer cancel()

	type reply struct {
		value string
		err   error
	}
	replies := make(chan reply, len(replicas))

	for _, replica := range replicas {
		go func() {
			value, err := replica(ctx)
			replies <- reply{value, err}
		}()
	}

	var failures []error
	for range replicas {
		select {
		case r := <-replies:
			if r.err == nil {
				return r.value, nil
			}
			failures = append(failures, r.err)
		case <-ctx.Done():
			return "", ctx.Err()
		}
	}
	return "", errors.Join(failures...)
}
