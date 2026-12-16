package historybuffer

func Add(history []string, action string) []string {
	return append(history, action)
}

func Recent(history []string, n int) []string {
	return history[len(history)-n:]
}

func Without(history []string, action string) []string {
	result := history[:0]
	for _, a := range history {
		if a != action {
			result = append(result, a)
		}
	}
	return result
}
