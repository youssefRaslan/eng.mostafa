document.addEventListener("DOMContentLoaded", () => {
    // Determine the container (try global, fallback to hero)
    const container = document.getElementById("global-steel-bg-container") || document.getElementById("hero-steel-bg-container");
    if (!container) return;

    const canvas = document.createElement('canvas');
    const ctx = canvas.getContext('2d');
    container.appendChild(canvas);

    let width, height;
    function resize() {
        width = container.clientWidth;
        height = container.clientHeight || window.innerHeight; // fallback if fixed container
        canvas.width = width;
        canvas.height = height;
    }
    window.addEventListener('resize', resize);
    resize();

    // 1. Structural Nodes (The connections/bolts)
    const nodes = [];
    const nodeCount = Math.floor(width / 30); // scale nodes by screen size

    class Node {
        constructor() {
            this.x = Math.random() * width;
            this.y = -Math.random() * height * 2; 
            this.targetY = Math.random() * height; 
            this.vy = Math.random() * 1.5 + 0.5; 
            this.radius = Math.random() * 2 + 1;
            this.settled = false;
        }

        update() {
            if (!this.settled) {
                this.y += this.vy;
                if (this.y >= this.targetY) {
                    this.y = this.targetY;
                    this.settled = true;
                }
            } else {
                this.y += Math.sin(Date.now() / 1000 + this.x) * 0.1;
                // Add tiny parallax offset
                const scrollY = window.scrollY || 0;
                this.y -= scrollY * 0.0001; 
            }
        }

        draw() {
            ctx.beginPath();
            ctx.arc(this.x, this.y, this.radius, 0, Math.PI * 2);
            ctx.fillStyle = "rgba(124, 92, 255, 0.4)"; 
            ctx.shadowBlur = 5;
            ctx.shadowColor = "rgba(124, 92, 255, 0.8)";
            ctx.fill();
            ctx.shadowBlur = 0; // reset for next drawing
        }
    }

    for (let i = 0; i < nodeCount; i++) {
        nodes.push(new Node());
    }

    // 2. Skyscraper Silhouettes (Background Layers)
    const buildings = [];
    const buildingCount = 5;

    class Building {
        constructor() {
            this.width = Math.random() * 100 + 80;
            this.x = Math.random() * (width - this.width);
            this.targetHeight = height * (0.4 + Math.random() * 0.4);
            this.currentHeight = 0;
            this.growSpeed = Math.random() * 2 + 1;
            this.parallaxFactor = Math.random() * 0.3 + 0.1;
            this.gridCells = Math.floor(this.width / 20);
        }

        update(scrollY) {
            if (this.currentHeight < this.targetHeight) {
                this.currentHeight += this.growSpeed;
            }
            this.y = height - this.currentHeight + (scrollY * this.parallaxFactor);
        }

        draw() {
            // Draw Structural Outline outline
            ctx.strokeStyle = "rgba(124, 92, 255, 0.1)";
            ctx.lineWidth = 1;
            ctx.strokeRect(this.x, this.y, this.width, this.currentHeight);

            // Draw internal cross-bracing (X beams)
            const cellHeight = 30;
            const rows = Math.floor(this.currentHeight / cellHeight);

            ctx.beginPath();
            for(let r=0; r < rows; r++) {
               const yLevel = this.y + r * cellHeight;
               ctx.moveTo(this.x, yLevel);
               ctx.lineTo(this.x + this.width, yLevel + cellHeight);

               ctx.moveTo(this.x + this.width, yLevel);
               ctx.lineTo(this.x, yLevel + cellHeight);
            }
            ctx.strokeStyle = "rgba(184, 191, 211, 0.05)";
            ctx.stroke();
        }
    }

    for(let i=0; i<buildingCount; i++) {
        buildings.push(new Building());
    }

    function animate() {
        ctx.clearRect(0, 0, width, height);
        const scrollY = window.scrollY || 0;

        // Draw Buildings first (background)
        buildings.forEach(b => {
            b.update(scrollY);
            b.draw();
        });

        // Draw Nodes and Connecting Beams (Foreground)
        nodes.forEach(node => {
            node.update();
            node.draw();
        });

        ctx.lineWidth = 1;
        for (let i = 0; i < nodes.length; i++) {
            for (let j = i + 1; j < nodes.length; j++) {
                const dx = nodes[i].x - nodes[j].x;
                const dy = nodes[i].y - nodes[j].y;
                const dist = Math.sqrt(dx * dx + dy * dy);

                if (dist < 180) {
                    const opacity = 1 - (dist / 180);
                    ctx.beginPath();
                    ctx.moveTo(nodes[i].x, nodes[i].y);
                    ctx.lineTo(nodes[j].x, nodes[j].y);

                    if(dist < 50) {
                        ctx.strokeStyle = `rgba(124, 92, 255, ${opacity * 0.4})`; // Neon purple closer beams
                    } else {
                        ctx.strokeStyle = `rgba(184, 191, 211, ${opacity * 0.2})`; // Standard steel
                    }
                    ctx.stroke();
                }
            }
        }

        requestAnimationFrame(animate);
    }

    animate();
});