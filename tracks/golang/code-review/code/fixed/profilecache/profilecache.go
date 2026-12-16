package profilecache

import "sync"

type entry struct {
	once  sync.Once
	value string
	err   error
}

type Cache struct {
	mu    sync.Mutex
	items map[string]*entry
	load  func(string) (string, error)
}

func New(load func(string) (string, error)) *Cache {
	return &Cache{items: map[string]*entry{}, load: load}
}

func (c *Cache) Get(key string) (string, error) {
	c.mu.Lock()
	e, ok := c.items[key]
	if !ok {
		e = &entry{}
		c.items[key] = e
	}
	c.mu.Unlock()

	e.once.Do(func() {
		e.value, e.err = c.load(key)
		if e.err != nil {
			c.mu.Lock()
			delete(c.items, key)
			c.mu.Unlock()
		}
	})
	return e.value, e.err
}

func (c *Cache) Len() int {
	c.mu.Lock()
	defer c.mu.Unlock()
	return len(c.items)
}
