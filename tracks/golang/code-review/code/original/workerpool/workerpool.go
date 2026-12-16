package workerpool

import "sync"

func Process(jobs []int, workers int, work func(int) (int, error)) ([]int, error) {
	input := make(chan int)
	errs := make(chan error)
	var results []int
	var wg sync.WaitGroup

	for i := 0; i < workers; i++ {
		go func() {
			wg.Add(1)
			defer wg.Done()
			for job := range input {
				result, err := work(job)
				if err != nil {
					errs <- err
					return
				}
				results = append(results, result)
			}
		}()
	}

	for _, job := range jobs {
		input <- job
	}
	close(input)
	wg.Wait()

	select {
	case err := <-errs:
		return nil, err
	default:
		return results, nil
	}
}
