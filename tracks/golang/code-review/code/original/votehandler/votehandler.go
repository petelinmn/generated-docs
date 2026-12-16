package votehandler

import (
	"encoding/json"
	"io"
	"net/http"
)

type Poll struct {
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
	data, _ := io.ReadAll(r.Body)

	var vote struct {
		Option string `json:"option"`
	}
	if err := json.Unmarshal(data, &vote); err != nil {
		http.Error(w, err.Error(), http.StatusBadRequest)
	}

	p.votes[vote.Option]++
	w.WriteHeader(http.StatusNoContent)
}

func (p *Poll) Votes() map[string]int {
	return p.votes
}
