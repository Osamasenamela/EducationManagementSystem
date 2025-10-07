// Enhanced Offline Mode Support for Education Management System
class OfflineManager {
    constructor() {
        this.isOnline = navigator.onLine;
        this.syncQueue = [];
        this.syncInProgress = false;
        this.init();
    }

    init() {
        // Listen for online/offline events
        window.addEventListener('online', () => this.handleOnline());
        window.addEventListener('offline', () => this.handleOffline());
        
        // Check if we're online
        this.updateOnlineStatus();
        
        // Try to sync any pending data
        this.syncPendingData();
        
        // Add smooth animations
        this.addAnimations();
        
        // Initialize tooltips
        this.initTooltips();
    }

    updateOnlineStatus() {
        this.isOnline = navigator.onLine;
        this.updateUI();
    }

    handleOnline() {
        console.log('Connection restored');
        this.isOnline = true;
        this.updateUI();
        this.syncPendingData();
    }

    handleOffline() {
        console.log('Connection lost - entering offline mode');
        this.isOnline = false;
        this.updateUI();
    }

    updateUI() {
        const statusIndicator = document.getElementById('connection-status');
        if (statusIndicator) {
            if (this.isOnline) {
                statusIndicator.innerHTML = '<span class="badge bg-success">Online</span>';
            } else {
                statusIndicator.innerHTML = '<span class="badge bg-warning">Offline</span>';
            }
        }

        // Show/hide offline banner
        const offlineBanner = document.getElementById('offline-banner');
        if (offlineBanner) {
            offlineBanner.style.display = this.isOnline ? 'none' : 'block';
        }
    }

    // Store data locally when offline
    storeOfflineData(key, data) {
        try {
            const offlineData = JSON.parse(localStorage.getItem('offlineData') || '{}');
            offlineData[key] = {
                data: data,
                timestamp: new Date().toISOString()
            };
            localStorage.setItem('offlineData', JSON.stringify(offlineData));
            console.log(`Data stored offline: ${key}`);
        } catch (error) {
            console.error('Failed to store offline data:', error);
        }
    }

    // Retrieve data from local storage
    getOfflineData(key) {
        try {
            const offlineData = JSON.parse(localStorage.getItem('offlineData') || '{}');
            return offlineData[key]?.data || null;
        } catch (error) {
            console.error('Failed to retrieve offline data:', error);
            return null;
        }
    }

    // Add item to sync queue
    addToSyncQueue(operation, data) {
        const syncItem = {
            id: Date.now() + Math.random(),
            operation: operation,
            data: data,
            timestamp: new Date().toISOString()
        };
        
        this.syncQueue.push(syncItem);
        this.storeOfflineData('syncQueue', this.syncQueue);
        console.log('Added to sync queue:', syncItem);
    }

    // Sync pending data when online
    async syncPendingData() {
        if (!this.isOnline || this.syncQueue.length === 0 || this.syncInProgress) {
            return;
        }

        this.syncInProgress = true;
        console.log(`Syncing ${this.syncQueue.length} pending operations...`);
        
        // Show sync progress
        this.showSyncProgress();
        
        for (const item of [...this.syncQueue]) {
            try {
                await this.syncItem(item);
                this.syncQueue = this.syncQueue.filter(i => i.id !== item.id);
            } catch (error) {
                console.error('Failed to sync item:', item, error);
            }
        }
        
        this.storeOfflineData('syncQueue', this.syncQueue);
        this.syncInProgress = false;
        this.hideSyncProgress();
    }

    // Sync individual item
    async syncItem(item) {
        // This would make actual API calls to sync the data
        // For now, we'll just simulate the sync
        console.log('Syncing item:', item);
        
        // Simulate API call
        await new Promise(resolve => setTimeout(resolve, 1000));
        
        console.log('Item synced successfully:', item.id);
    }

    // Export data for offline use
    exportData() {
        try {
            const allData = JSON.parse(localStorage.getItem('offlineData') || '{}');
            const dataStr = JSON.stringify(allData, null, 2);
            const dataBlob = new Blob([dataStr], { type: 'application/json' });
            
            const link = document.createElement('a');
            link.href = URL.createObjectURL(dataBlob);
            link.download = `education-data-${new Date().toISOString().split('T')[0]}.json`;
            link.click();
            
            console.log('Data exported successfully');
        } catch (error) {
            console.error('Failed to export data:', error);
        }
    }

    // Import data from file
    importData(file) {
        const reader = new FileReader();
        reader.onload = (e) => {
            try {
                const data = JSON.parse(e.target.result);
                localStorage.setItem('offlineData', JSON.stringify(data));
                console.log('Data imported successfully');
                location.reload(); // Refresh to load new data
            } catch (error) {
                console.error('Failed to import data:', error);
                alert('Invalid data file');
            }
        };
        reader.readAsText(file);
    }
}

    // Add smooth animations
    addAnimations() {
        // Add fade-in animation to cards
        const cards = document.querySelectorAll('.card');
        cards.forEach((card, index) => {
            card.style.opacity = '0';
            card.style.transform = 'translateY(20px)';
            card.style.transition = 'all 0.5s ease';
            
            setTimeout(() => {
                card.style.opacity = '1';
                card.style.transform = 'translateY(0)';
            }, index * 100);
        });
    }

    // Initialize tooltips
    initTooltips() {
        // Initialize Bootstrap tooltips
        const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl);
        });
    }

    // Show sync progress
    showSyncProgress() {
        const progressDiv = document.createElement('div');
        progressDiv.id = 'sync-progress';
        progressDiv.className = 'alert alert-info';
        progressDiv.innerHTML = `
            <div class="d-flex align-items-center">
                <div class="spinner-border spinner-border-sm me-2" role="status"></div>
                <span>Syncing offline data...</span>
            </div>
        `;
        document.body.insertBefore(progressDiv, document.body.firstChild);
    }

    // Hide sync progress
    hideSyncProgress() {
        const progressDiv = document.getElementById('sync-progress');
        if (progressDiv) {
            progressDiv.remove();
        }
    }
}

// Initialize offline manager
const offlineManager = new OfflineManager();

// Add offline banner to the page
document.addEventListener('DOMContentLoaded', function() {
    // Add connection status indicator to navbar
    const navbar = document.querySelector('.navbar-nav');
    if (navbar) {
        const statusItem = document.createElement('li');
        statusItem.className = 'nav-item';
        statusItem.innerHTML = '<span id="connection-status" class="navbar-text"></span>';
        navbar.appendChild(statusItem);
    }

    // Add offline banner
    const body = document.body;
    const offlineBanner = document.createElement('div');
    offlineBanner.id = 'offline-banner';
    offlineBanner.className = 'alert alert-warning alert-dismissible fade show';
    offlineBanner.style.display = 'none';
    offlineBanner.innerHTML = `
        <strong>Offline Mode:</strong> You are currently offline. Some features may be limited. 
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    body.insertBefore(offlineBanner, body.firstChild);

    // Add smooth scrolling
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        });
    });

    // Add loading states to forms
    document.querySelectorAll('form').forEach(form => {
        form.addEventListener('submit', function() {
            const submitBtn = this.querySelector('button[type="submit"]');
            if (submitBtn) {
                submitBtn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Processing...';
                submitBtn.disabled = true;
            }
        });
    });
});
