package historybuffer

import "slices"

func Add(history []string, action string) []string {
	return append(slices.Clip(history), action)
}

func Recent(history []string, n int) []string {
	start := max(len(history)-max(n, 0), 0)
	return slices.Clone(history[start:])
}

func Without(history []string, action string) []string {
	result := make([]string, 0, len(history))
	for _, a := range history {
		if a != action {
			result = append(result, a)
		}
	}
	return result
}
