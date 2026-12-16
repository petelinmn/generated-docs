package carttotal

import "strconv"

type Item struct {
	SKU   string
	Price int64
	Qty   string
}

func Total(items []Item) (int64, error) {
	var total int64
	for _, item := range items {
		qty, _ := strconv.Atoi(item.Qty)
		total += item.Price * int64(qty)
	}
	return total, nil
}

func ApplyDiscount(items []Item, percent int) {
	for _, item := range items {
		item.Price -= item.Price * int64(percent/100)
	}
}

func Count(items []Item) map[string]int {
	var counts map[string]int
	for _, item := range items {
		counts[item.SKU]++
	}
	return counts
}
