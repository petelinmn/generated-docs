package workerpool

import (
	"sync"
	"sync/atomic"
)

func Process(jobs []int, workers int, work func(int) (int, error)) ([]int, error) {
	results := make([]int, len(jobs))
	var next atomic.Int64
	var failed atomic.Bool
	var once sync.Once
	var first error
	var wg sync.WaitGroup

	for range max(workers, 1) {
		wg.Go(func() {
			for !failed.Load() {
				i := int(next.Add(1)) - 1
				if i >= len(jobs) {
					return
				}
				result, err := work(jobs[i])
				if err != nil {
					once.Do(func() { first = err })
					failed.Store(true)
					return
				}
				results[i] = result
			}
		})
	}

	wg.Wait()
	if first != nil {
		return nil, first
	}
	return results, nil
}
