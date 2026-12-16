package firstreply

import "context"

type Replica func(ctx context.Context) (string, error)

func First(ctx context.Context, replicas []Replica) (string, error) {
	results := make(chan string)

	for _, replica := range replicas {
		go func() {
			value, err := replica(context.Background())
			if err == nil {
				results <- value
			}
		}()
	}

	return <-results, nil
}
