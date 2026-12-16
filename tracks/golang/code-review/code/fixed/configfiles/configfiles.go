package configfiles

import (
	"bufio"
	"errors"
	"fmt"
	"io/fs"
	"strings"
)

func Load(fsys fs.FS, names []string) (map[string]string, error) {
	config := map[string]string{}
	for _, name := range names {
		if err := loadFile(fsys, name, config); err != nil {
			return nil, fmt.Errorf("load %s: %w", name, err)
		}
	}
	return config, nil
}

func loadFile(fsys fs.FS, name string, config map[string]string) error {
	file, err := fsys.Open(name)
	if errors.Is(err, fs.ErrNotExist) {
		return nil
	}
	if err != nil {
		return err
	}
	defer file.Close()

	scanner := bufio.NewScanner(file)
	for line := 1; scanner.Scan(); line++ {
		text := strings.TrimSpace(scanner.Text())
		if text == "" || strings.HasPrefix(text, "#") {
			continue
		}
		key, value, found := strings.Cut(text, "=")
		if !found {
			return fmt.Errorf("line %d: no '='", line)
		}
		config[key] = value
	}
	return scanner.Err()
}
