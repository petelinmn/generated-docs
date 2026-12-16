package profilecache

import "sync"

type Cache struct {
	mu    sync.Mutex
	items map[string]string
	load  func(string) (string, error)
}

func New(load func(string) (string, error)) *Cache {
	return &Cache{items: map[string]string{}, load: load}
}

func (c *Cache) Get(key string) (string, error) {
	c.mu.Lock()
	value, ok := c.items[key]
	c.mu.Unlock()
	if ok {
		return value, nil
	}

	value, err := c.load(key)

	c.mu.Lock()
	c.items[key] = value
	c.mu.Unlock()
	return value, err
}

func (c Cache) Len() int {
	c.mu.Lock()
	defer c.mu.Unlock()
	return len(c.items)
}
