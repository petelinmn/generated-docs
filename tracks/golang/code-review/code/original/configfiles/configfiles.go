package configfiles

import (
	"bufio"
	"io/fs"
	"strings"
)

func Load(fsys fs.FS, names []string) (map[string]string, error) {
	config := map[string]string{}
	for _, name := range names {
		file, err := fsys.Open(name)
		if err != nil {
			continue
		}
		defer file.Close()

		scanner := bufio.NewScanner(file)
		for scanner.Scan() {
			parts := strings.Split(scanner.Text(), "=")
			if len(parts) == 2 {
				config[parts[0]] = parts[1]
			}
		}
	}
	return config, nil
}
