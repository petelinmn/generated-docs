package votehandler

import (
	"encoding/json"
	"errors"
	"maps"
	"net/http"
	"sync"
)

type Poll struct {
	mu    sync.Mutex
	votes map[string]int
}

func NewPoll(options ...string) *Poll {
	votes := map[string]int{}
	for _, o := range options {
		votes[o] = 0
	}
	return &Poll{votes: votes}
}

func (p *Poll) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	if r.Method != http.MethodPost {
		w.Header().Set("Allow", http.MethodPost)
		http.Error(w, "method not allowed", http.StatusMethodNotAllowed)
		return
	}

	var vote struct {
		Option string `json:"option"`
	}
	if err := json.NewDecoder(http.MaxBytesReader(w, r.Body, 1024)).Decode(&vote); err != nil {
		var tooLarge *http.MaxBytesError
		if errors.As(err, &tooLarge) {
			http.Error(w, "request too large", http.StatusRequestEntityTooLarge)
			return
		}
		http.Error(w, "bad request", http.StatusBadRequest)
		return
	}

	if !p.add(vote.Option) {
		http.Error(w, "unknown option", http.StatusBadRequest)
		return
	}
	w.WriteHeader(http.StatusNoContent)
}

func (p *Poll) add(option string) bool {
	p.mu.Lock()
	defer p.mu.Unlock()
	if _, ok := p.votes[option]; !ok {
		return false
	}
	p.votes[option]++
	return true
}

func (p *Poll) Votes() map[string]int {
	p.mu.Lock()
	defer p.mu.Unlock()
	return maps.Clone(p.votes)
}
