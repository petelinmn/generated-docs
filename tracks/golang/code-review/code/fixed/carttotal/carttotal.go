package carttotal

import (
	"fmt"
	"strconv"
)

type Item struct {
	SKU   string
	Price int64
	Qty   string
}

func Total(items []Item) (int64, error) {
	var total int64
	for _, item := range items {
		qty, err := strconv.Atoi(item.Qty)
		if err != nil {
			return 0, fmt.Errorf("quantity of %s: %w", item.SKU, err)
		}
		if qty <= 0 {
			return 0, fmt.Errorf("quantity of %s must be positive, got %d", item.SKU, qty)
		}
		total += item.Price * int64(qty)
	}
	return total, nil
}

func ApplyDiscount(items []Item, percent int) {
	for i := range items {
		items[i].Price -= items[i].Price * int64(percent) / 100
	}
}

func Count(items []Item) map[string]int {
	counts := make(map[string]int, len(items))
	for _, item := range items {
		counts[item.SKU]++
	}
	return counts
}
